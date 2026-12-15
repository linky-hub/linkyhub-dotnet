# LinkyHub.Model.PagesThemeRequestThemeResponsiveMobileComponentsPageSettingsSeo
Search indexing and share meta. Title and description templates: seoTitle / seoDescription labels.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Index** | **bool** | Let search engines list the page. Default true (drafts and locked pages are never indexed). | [optional] 
**Follow** | **bool** | Let search engines follow the page’s links. Default true. | [optional] 
**Noarchive** | **bool** | Ask search engines not to keep a cached copy. Default false. | [optional] 
**Noimageindex** | **bool** | Ask search engines not to index the page’s images. Default false. | [optional] 
**OgType** | **string** | Open Graph type. Default profile. | [optional] 
**TwitterCard** | **string** | X/Twitter card size. Default summary_large_image. | [optional] 
**TwitterHandle** | **string** | The creator’s X handle (twitter:creator). | [optional] 
**OgImageAlt** | **string** | Alt text of the share image. Default the page title. | [optional] 
**SiteName** | **string** | og:site_name, {name}/{username} filled in. Default {name}. | [optional] 
**TwitterSite** | **string** | twitter:site handle. Default none. | [optional] 
**LockedPreview** | **string** | Password-protected pages: full shares name and bio as usual; minimal shares only the name. Default full. | [optional] 
**ShareImageHost** | **string** | Served through your own site (proxy): site links the share image on your address (needs a proxy snippet copied after this option existed). Default linkyhub. | [optional] 
**SchemaType** | **string** | What the page is about. Default Person. | [optional] 
**SchemaSameAs** | **string** | auto: the social links become sameAs. Default auto. | [optional] 
**SchemaBlocks** | **bool** | Include the blocks’ nodes (FAQ, products, events, reviews, videos, locations, releases). Default true. | [optional] 
**IncludeInSitemap** | **bool** | List the page in sitemaps. Default true (never when not indexed). | [optional] 
**VerifyGoogle** | **string** | google-site-verification content. | [optional] 
**VerifyBing** | **string** | msvalidate.01 content. | [optional] 
**VerifyPinterest** | **string** | p:domain_verify content. | [optional] 
**VerifyYandex** | **string** | yandex-verification content. | [optional] 
**VerifyFacebook** | **string** | facebook-domain-verification content. | [optional] 
**TitleSuffix** | **string** | Appended to the title, e.g. \&quot; | Shop\&quot;. Default none. | [optional] 
**DescriptionMaxLength** | **int** | Trim the description at a word boundary to this length. Unset &#x3D; as written. | [optional] 
**OgLocale** | **bool** | Emit og:locale and og:locale:alternate from the page’s languages. Default true. | [optional] 
**Canonical** | **string** | auto: site URL &gt; custom domain &gt; Linky Hub URL; verified: like auto, but the site URL only once the site check has passed; url: canonicalUrl. Default auto. | [optional] 
**CanonicalUrl** | **string** | The canonical when canonical is url. | [optional] 
**SiteRecheckDays** | **int** | canonical verified: re-run the site check this often (days); a site that no longer serves the page loses the mark. 0 &#x3D; never. Default 7. | [optional] 
**AiCrawlers** | **string** | On a custom domain, robots.txt allows or blocks AI crawlers (GPTBot, ClaudeBot, PerplexityBot…). Default allow. | [optional] 
**LlmsTxt** | **bool** | Serve an llms.txt for the page (/{username}/llms.txt, /llms.txt on a custom domain). Default false. | [optional] 
**IndexNow** | **bool** | Tell IndexNow engines (Bing, Yandex…) when the page changes. Default false. | [optional] 
**RenameRedirectDays** | **int** | After a username change, the old /{username} redirects here for this many days. Default 0 (off). | [optional] 
**PreloadHero** | **bool** | Load the header avatar first (fetchpriority&#x3D;high) for a faster LCP. Default false. | [optional] 
**ListInSitemap** | **bool** | List the page in the linkyhub.net sitemap. Default false. | [optional] 
**SitemapPriority** | **decimal** | Sitemap priority, 0–1. Default 0.5 (not emitted when unset). | [optional] 
**FocusKeyword** | **string** | Keyword the SEO checklist looks for in title, description, name and alt text. | [optional] 
**Checklist** | **bool** | Show the SEO checklist in the editor. Default true. | [optional] 
**PublishWarnings** | **bool** | Show the count of open SEO checklist items on the Publish button. Default true. | [optional] 
**PreviewTargets** | **string** | Previews in the SEO tab: all (Google, iMessage, X), google, share (iMessage and X) or none. Default all. | [optional] 
**StructuredData** | **bool** | One schema.org JSON-LD graph: ProfilePage and its entity, plus FAQ, products, events, reviews, videos, releases and locations from blocks (schemaBlocks; each block can opt out). Default false. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

