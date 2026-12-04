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

    Public Class ImageComparisonResultsEvent
        Inherits AllBinaryEventObject
        Public f_imageComparisonResult As ImageComparisonResult
    

        Public Sub New(ByVal anyType As Object, ByVal imageComparisonInfo As ImageComparisonResult)
            MyBase.New(anyType)
        
        Me.setImageComparisonResult(imageComparisonInfo)
        End Sub
    

        Public Overridable Overloads Function getImageComparisonResult() As ImageComparisonResult
        Return Me.f_imageComparisonResult
        End Function
    

        Public Overridable Overloads Sub setImageComparisonResult(ByVal imageComparisonResult_ As ImageComparisonResult)
        Me.f_imageComparisonResult = imageComparisonResult_
        End Sub
    End Class

End Namespace

