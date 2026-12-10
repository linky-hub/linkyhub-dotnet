// Generators treat a required property typed [T, "null"] as must-be-present-and-non-null,
// so a real null from the API fails to parse. Drop such properties from `required`.
const fs = require("fs");
const [src, out] = process.argv.slice(2);
const spec = JSON.parse(fs.readFileSync(src, "utf8"));
const nullable = (s) => s && ((Array.isArray(s.type) && s.type.includes("null")) || s.nullable === true ||
  (s.anyOf || s.oneOf || []).some((x) => x.type === "null"));
(function walk(n) {
  if (Array.isArray(n)) return n.forEach(walk);
  if (!n || typeof n !== "object") return;
  if (Array.isArray(n.required) && n.properties) {
    n.required = n.required.filter((k) => !nullable(n.properties[k]));
    if (!n.required.length) delete n.required;
  }
  Object.values(n).forEach(walk);
})(spec);
fs.writeFileSync(out, JSON.stringify(spec, null, 2));
