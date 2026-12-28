module ellen-auth-go-website-example

go 1.21

require ellen-auth-sdk v0.0.0

// The SDK is vendored in ./ellenauth (copy of ../../../sdk/go) so this
// project builds standalone. Refresh with scripts/sync-vendored-sdk.ps1.
replace ellen-auth-sdk => ./ellenauth
