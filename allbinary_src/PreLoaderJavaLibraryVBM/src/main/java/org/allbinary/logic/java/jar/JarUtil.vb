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

    Public Class JarUtil
        Public f_jarURL As URL
    

        Public Sub New(ByVal jarURL As URL)
        Me.f_jarURL = jarURL
        End Sub
    

        Public Overridable Overloads Sub show()
        Dim cache As SByte() = New SByte((1024) - 1) {}
        Try
            Dim conn As URLConnection = Me.f_jarURL.openConnection()
            Dim jis As JarInputStream = New JarInputStream(conn.getInputStream())
            Do While True
                Dim entry As JarEntry = jis.getNextJarEntry()
                If entry IsNot Nothing Then
                    If Not (entry.isDirectory()) Then
                        Dim offset As Integer = 0
                        Dim i As Integer = 0
                        Do While (JR.assign(i, jis.read(cache, offset, cache.Length - offset))) <> (-1)
                            offset = offset + i
                            If offset >= cache.Length Then
                                Dim newcache As SByte() = New SByte((cache.Length + 1024) - 1) {}
                                JSystem.arraycopy(cache, 0, newcache, 0, cache.Length)
                                cache = newcache
                            End If
                        jcontinue2:
                        Loop
                        jbreak2:
                        Dim tmp As SByte() = New SByte((offset) - 1) {}
                        JSystem.arraycopy(cache, 0, tmp, 0, offset)
                        JSystem.f_out.println(entry.getName())
                    End If
                Else
                    GoTo jbreak1
                End If
            jcontinue1:
            Loop
            jbreak1:
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JIOException Then
                Dim ex As JIOException = jt1
            JSystem.f_err.println(ex)
            ex.printStackTrace()
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Shared Overloads Sub main(ByVal args As String())
        Call New JarUtil(New URL("file:///G:/mnt/bc/mydev/working/j2me/MiniSpaceWars/MiniSpaceWars/dist/MiniSpaceWars.jar")).show()
        End Sub
    End Class

End Namespace

