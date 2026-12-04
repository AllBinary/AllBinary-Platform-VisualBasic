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

    Public Interface CategoryHierarchyInterface
        Overloads Function getLevel() As Integer
        Overloads Function getLevelString() As String
        Overloads Function getRoot() As CategoryInterface
        Overloads Function getParent() As CategoryInterface
        Overloads Sub setLevel(ByVal level As Integer)
        Overloads Sub setRoot(ByVal categoryInterface_ As CategoryInterface)
        Overloads Sub setParent(ByVal categoryInterface_ As CategoryInterface)
    End Interface

End Namespace

