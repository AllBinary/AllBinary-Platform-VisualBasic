' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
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

    Public Class FileUtil2
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_streamUtil As StreamUtil
        Public Shared f_instance As FileUtil2

        Shared Sub New()
            FileUtil2.f_instance = New FileUtil2()
        End Sub

        Private Sub jfields_FileUtil2()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_streamUtil = StreamUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As FileUtil2
        Return FileUtil2.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_FileUtil2()
        End Sub
    

        Public Overridable Overloads Function loadFileAsList(ByVal file_ As AbFile, ByVal max As Integer, ByVal byteArray1 As SByte()) As BasicArrayList
        Dim inputStream_ As AbFileInputStream = Nothing
        Try
            inputStream_ = AbFileInputStream.createFromAbFile(file_)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_ADD, e)
            Else
                Throw
            End If
        End Try
        Return SimpleFileUtil.getInstance().loadFileAsList(inputStream_, max, byteArray1)
        End Function
    End Class

End Namespace

