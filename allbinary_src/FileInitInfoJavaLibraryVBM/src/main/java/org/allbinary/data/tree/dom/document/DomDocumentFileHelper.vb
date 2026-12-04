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

    Public Class DomDocumentFileHelper
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function createDocument(ByVal xmlFile As AbFile) As Document
        Try
            Return DomDocumentHelper.create(AbFileInputStream.createFromAbFile(xmlFile))
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Shared Overloads Sub save(ByVal file_ As AbFile, ByVal document_ As Document)
        Dim dataOutputStream_ As AbDataOutputStream = Nothing
        Try
            Dim copyTransformerFactory As TransformerFactory = TransformerFactory.newInstance()
            Dim copyTransformer As Transformer = copyTransformerFactory.newTransformer()
            Dim domSource As DOMSource = New DOMSource(document_)
            If file_.isFile() Then
                file_.delete()
            End If
            file_.createNewFile()
            dataOutputStream_ = DataOutputStreamFactory.getInstance().getInstanceForAbFile(file_)
            Dim streamResult As StreamResult = New StreamResult(dataOutputStream_)
            copyTransformer.transform(domSource, streamResult)
            dataOutputStream_.flush()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        Finally
            StreamUtil.getInstance().close(dataOutputStream_)
        End Try
        End Sub
    End Class

End Namespace

