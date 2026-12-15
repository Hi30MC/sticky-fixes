dotnet build ./StickyFixes

cp tasks.txt ../../sticky_fixes_test_env/tasks.txt
(cd ../../sticky_fixes_test_env && ./OpusMutatum)
