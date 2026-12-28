module ellen-auth-go-website-example

go 1.21

require ellen-auth-sdk v0.0.0

// The SDK is vendored in ./ellenauth (copy of ../../../sdk/go) so this
// project builds standalone. Refresh by copying the updated file from sdk/.
replace ellen-auth-sdk => ./ellenauth
