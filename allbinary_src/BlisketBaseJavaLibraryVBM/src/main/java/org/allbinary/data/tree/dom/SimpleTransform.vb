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

    Public Class SimpleTransform
        Public f_xsltFilePath As AbPath
        Public f_dataFilePath As AbPath
    

        Public Sub New(ByVal xsltFilePath As AbPath, ByVal dataFilePath As AbPath)
        Me.f_xsltFilePath = xsltFilePath
        Me.f_dataFilePath = dataFilePath
        End Sub
    

        Public Overridable Overloads Function transform() As String
        Dim inputStream_ As AbFileLocalInputStream = New AbFileLocalInputStream(AbFile.createAbFileFromAbPath(Me.f_xsltFilePath))
        Dim document_ As Document = DomDocumentHelper.create(New AbFileLocalInputStream(AbFile.createAbFileFromAbPath(Me.f_dataFilePath)))
        Dim result As String = XslHelper.getInstance().translate(New StreamSource(inputStream_), New StreamSource(New StringBufferInputStream(XmlDocumentHelper.toString(document_))))
        Return result
        End Function
    End Class

End Namespace

