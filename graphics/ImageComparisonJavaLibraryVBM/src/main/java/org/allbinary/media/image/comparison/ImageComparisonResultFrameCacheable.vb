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

    Public Class ImageComparisonResultFrameCacheable
        Implements CacheableInterface
        Public f_frame As Object
        Public f_imageComparisonResult As ImageComparisonResult
    

        Public Sub New(ByVal imageComparisonResult_ As ImageComparisonResult, ByVal frame As Object)
        Me.setImageComparisonResult(imageComparisonResult_)
        Me.f_frame = frame
        End Sub
    

        Public Overridable Overloads Function getKey() As Object
        Return Me.f_frame
        End Function
    

        Public Overridable Overloads Function getFrame() As Object
        Return Me.f_frame
        End Function
    

        Public Overridable Overloads Sub setFrame(ByVal frame As Object)
        Me.f_frame = frame
        End Sub
    

        Public Overridable Overloads Function getImageComparisonResult() As ImageComparisonResult
        Return Me.f_imageComparisonResult
        End Function
    

        Public Overridable Overloads Sub setImageComparisonResult(ByVal imageComparisonResult_ As ImageComparisonResult)
        Me.f_imageComparisonResult = imageComparisonResult_
        End Sub
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(JR.getClass(Me))
        stringBuffer.append(" Frame: ")
        stringBuffer.appendlong(Me.getFrame())
        Return JR.toString(stringBuffer)
        End Function

        Private Function jimpl_CacheableInterface_getKey_1() As Object Implements CacheableInterface.getKey
            Return Me.getKey()
        End Function
    End Class

End Namespace

