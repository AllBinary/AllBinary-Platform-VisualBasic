' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2011 AllBinary
' 
' By agreeing to this license you and any business entity you represent are
' legally bound to the AllBinary Open License Version 1 legal agreement.
' 
' You may obtain the AllBinary Open License Version 1 legal agreement from
' AllBinary or the root directory of AllBinary's AllBinary Platform repository.
' 
' Created By: Travis Berthelot
'  
Namespace AllBinary

    Public Interface ImageActionScriptOutputInterface
        Inherits ProfileActionScriptOutputInterface
        Overloads Function getImageTypes() As ImageTypes
        Overloads Sub setImageTypes(ByVal imageTypes_ As ImageTypes)
        Overloads Function isSaved() As Boolean
        Overloads Sub setSaved(ByVal saved As Boolean)
        Overloads Function isDisplay() As Boolean
        Overloads Sub setDisplay(ByVal display As Boolean)
        Overloads Sub log()
    End Interface

End Namespace

