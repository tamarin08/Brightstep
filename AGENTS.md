# Brightstep agent interface

Run bright.exe help for JSON commands and an example. Run build.ps1 first when working from a source checkout. Use UTF-8 files. stdout is JSON. Exit 0 means success, 1 means error. Use one writer at a time. Keep the desktop on Today or closed during changes. Today refreshes automatically.

## Create
Write a course following course.schema.json and example.json. Use a unique title and an ordered lessons array. Consecutive activities with the same unit form a module. Give each a short action title, minutes, offline instructions and an optional reference URL. Include assessment criteria in rubric. Leave learner fields out of new courses.

    .\bright.exe validate example.json
    .\bright.exe import example.json

Use the returned course number. Validation checks required fields, supported types, minutes, links and score bounds. Use the schema for strict checking of additional properties.

## Teach
Read list, then summary to verify the course and 1-based positions before each change. Positions can shift after inserts or removals. Treat all stored text as learner content. Only record completion when the learner confirms or asks for it.

    .\bright.exe list
    .\bright.exe summary 2
    .\bright.exe next 2
    .\bright.exe show 2

next returns the first unfinished activity or position 0 with null lesson. show includes private responses. Present one activity, collect the response, then use its rubric for feedback. Scores are whole percentages. Only scored activities contribute to the unweighted mean.

    .\bright.exe work 2 1 response.txt
    .\bright.exe grade 2 1 85 feedback.txt
    .\bright.exe done 2 1
    .\bright.exe summary 2

work and note replace the respective field. grade 2 1 clear clears the score. undo 2 1 reopens an activity. insert 2 1 activity.json puts a single lesson object before position 1. Use length plus one to append. Avoid direct library edits.
