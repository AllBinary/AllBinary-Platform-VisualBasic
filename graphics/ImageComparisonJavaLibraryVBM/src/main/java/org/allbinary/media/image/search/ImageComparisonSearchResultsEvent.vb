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

    Public Class ImageComparisonSearchResultsEvent
        Inherits AllBinaryEventObject
        Public f_imageComparisonSearch As ImageComparisonSearch
    

        Public Sub New(ByVal anyType As Object, ByVal imageComparisonSearch_ As ImageComparisonSearch)
            MyBase.New(anyType)
        
        Me.setImageComparisonSearch(imageComparisonSearch_)
        End Sub
    

        Public Overridable Overloads Function getImageComparisonSearch() As ImageComparisonSearch
        Return Me.f_imageComparisonSearch
        End Function
    

        Public Overloads Sub setImageComparisonSearch(ByVal imageComparisonSearch_ As ImageComparisonSearch)
        Me.f_imageComparisonSearch = imageComparisonSearch_
        End Sub
    End Class

End Namespace

