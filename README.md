# LucidBlocksDataExporter

## Usage
1. download and use [gdsdecomp](https://github.com/GDRETools/gdsdecomp) to decomplie a full lucy blocks project.
2. run the program, it will ask for the path to the lucid blocks folder.
3. profit. it will create an `ingredients.csv` and an `ingredients.db` litedb database, both containing all fusable items including all their stats, tags and other information that can be pulled from their `tres` files. 

## Useful Info
You can use [LiteDB.Studio](https://github.com/litedb-org/LiteDB.Studio) to open the database file to manually query it, or it can be loaded in another c# project using LiteDB.