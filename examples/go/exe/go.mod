module ellen-auth-go-example

go 1.21

require ellen-auth-sdk v0.0.0

// The one unified SDK file lives in ../../sdk/go — referenced by path, not copied.
replace ellen-auth-sdk => ../../../sdk/go
