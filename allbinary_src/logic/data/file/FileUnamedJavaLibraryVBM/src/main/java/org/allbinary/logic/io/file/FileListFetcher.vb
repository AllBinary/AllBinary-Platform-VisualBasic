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

    Public Class FileListFetcher
        Public f_subDirectory As SubDirectory
        Public Shared f_instance As FileListFetcher

        Shared Sub New()
            FileListFetcher.f_instance = New FileListFetcher()
        End Sub

        Public Sub New()
            Me.jfields_FileListFetcher()
        End Sub

        Private Sub jfields_FileListFetcher()
            Me.f_subDirectory = SubDirectory.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As FileListFetcher
        Return FileListFetcher.f_instance
        End Function
    

        Public Overridable Overloads Function getFiles(ByVal path As String) As BasicArrayList
        Try
            Dim files As BasicArrayList = Me.f_subDirectory.search(AbFile.createAbFile(path))
            Return files
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            e.printStackTrace()
            JSystem.f_out.println("Error: " & JR.str(e) & JR.str(("" & ChrW(10) & "Msg: ")) & JR.str(e.getMessage()))
            Else
                Throw
            End If
        End Try
        Return Nothing
        End Function
    

        Public Overridable Overloads Function getFiles(ByVal path As String, ByVal includeExtensions As String()) As BasicArrayList
        Try
            Dim includeExtensionBasicArrayList As BasicArrayList = New BasicArrayListD()
            Dim size As Integer = includeExtensions.Length
            If True Then
            Dim index As Integer = 0
            Do While index < size
                includeExtensionBasicArrayList.add(includeExtensions(index))
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
            Dim visitorFileFilter_ As VisitorFileFilter = New VisitorFileFilter(New DirectoryOrIncludeFileExtensionBooleanFileVisitor(includeExtensionBasicArrayList))
            Dim files As BasicArrayList = Me.f_subDirectory.search(visitorFileFilter_, AbFile.createAbFile(path))
            Return files
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            e.printStackTrace()
            JSystem.f_out.println("Error: " & JR.str(e) & JR.str(("" & ChrW(10) & "Msg: ")) & JR.str(e.getMessage()))
            Else
                Throw
            End If
        End Try
        Return Nothing
        End Function
    

        Public Overridable Overloads Function getFiles(ByVal path As String, ByVal includeExtension As String) As BasicArrayList
        Try
            Dim includeExtensionBasicArrayList As BasicArrayList = New BasicArrayListD()
            includeExtensionBasicArrayList.add(includeExtension)
            Dim visitorFileFilter_ As VisitorFileFilter = New VisitorFileFilter(New DirectoryOrIncludeFileExtensionBooleanFileVisitor(includeExtensionBasicArrayList))
            Dim files As BasicArrayList = Me.f_subDirectory.search(visitorFileFilter_, AbFile.createAbFile(path))
            Return files
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            e.printStackTrace()
            JSystem.f_out.println("Error: " & JR.str(e) & JR.str(("" & ChrW(10) & "Msg: ")) & JR.str(e.getMessage()))
            Else
                Throw
            End If
        End Try
        Return Nothing
        End Function
    

        Public Overridable Overloads Function getFiles(ByVal path As String, ByVal pathIncludes As String, ByVal includeExtension As String) As BasicArrayList
        Try
            Dim includeExtensionBasicArrayList As BasicArrayList = New BasicArrayListD()
            includeExtensionBasicArrayList.add(includeExtension)
            Dim visitorFileFilter_ As VisitorFileFilter = New VisitorFileFilter(New DirectoryOrIncludeFileExtensionBooleanFileVisitor(includeExtensionBasicArrayList, pathIncludes))
            Dim files As BasicArrayList = Me.f_subDirectory.search(visitorFileFilter_, AbFile.createAbFile(path))
            Return files
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            e.printStackTrace()
            JSystem.f_out.println("Error: " & JR.str(e) & JR.str(("" & ChrW(10) & "Msg: ")) & JR.str(e.getMessage()))
            Else
                Throw
            End If
        End Try
        Return Nothing
        End Function
    

        Public Overridable Overloads Function getTrackedFiles(ByVal path As String, ByVal includeExtensions As String()) As BasicArrayList
        Try
            Dim includeExtensionBasicArrayList As BasicArrayList = New BasicArrayListD()
            Dim size As Integer = includeExtensions.Length
            If True Then
            Dim index As Integer = 0
            Do While index < size
                includeExtensionBasicArrayList.add(includeExtensions(index))
            jcontinue2:
                index += 1
            Loop
            End If
            jbreak2:
            Dim visitorFileFilter_ As VisitorFileFilter = New VisitorFileFilter(New DirectoryOrIncludeFileExtensionAndTrackedBooleanFileVisitor(includeExtensionBasicArrayList))
            Dim files As BasicArrayList = Me.f_subDirectory.search(visitorFileFilter_, AbFile.createAbFile(path))
            Return files
        Catch jex5 As System.Exception
            Dim jt5 As Object = JR.throwable(jex5)
            If TypeOf jt5 Is JException Then
                Dim e As JException = jt5
            e.printStackTrace()
            JSystem.f_out.println("Error: " & JR.str(e) & JR.str(("" & ChrW(10) & "Msg: ")) & JR.str(e.getMessage()))
            Else
                Throw
            End If
        End Try
        Return Nothing
        End Function
    

        Public Overridable Overloads Function getTrackedFiles(ByVal path As String, ByVal includeExtension As String) As BasicArrayList
        Try
            Dim includeExtensionBasicArrayList As BasicArrayList = New BasicArrayListD()
            includeExtensionBasicArrayList.add(includeExtension)
            Dim visitorFileFilter_ As VisitorFileFilter = New VisitorFileFilter(New DirectoryOrIncludeFileExtensionAndTrackedBooleanFileVisitor(includeExtensionBasicArrayList))
            Dim files As BasicArrayList = Me.f_subDirectory.search(visitorFileFilter_, AbFile.createAbFile(path))
            Return files
        Catch jex6 As System.Exception
            Dim jt6 As Object = JR.throwable(jex6)
            If TypeOf jt6 Is JException Then
                Dim e As JException = jt6
            e.printStackTrace()
            JSystem.f_out.println("Error: " & JR.str(e) & JR.str(("" & ChrW(10) & "Msg: ")) & JR.str(e.getMessage()))
            Else
                Throw
            End If
        End Try
        Return Nothing
        End Function
    

        Public Overridable Overloads Function getDirectories(ByVal path As String) As BasicArrayList
        Try
            Dim visitorFileFilter_ As VisitorFileFilter = New VisitorFileFilter(New DirectoryBooleanFileVisitor())
            Dim files As BasicArrayList = Me.f_subDirectory.search(visitorFileFilter_, AbFile.createAbFile(path))
            Return files
        Catch jex7 As System.Exception
            Dim jt7 As Object = JR.throwable(jex7)
            If TypeOf jt7 Is JException Then
                Dim e As JException = jt7
            e.printStackTrace()
            JSystem.f_out.println("Error: " & JR.str(e) & JR.str(("" & ChrW(10) & "Msg: ")) & JR.str(e.getMessage()))
            Else
                Throw
            End If
        End Try
        Return Nothing
        End Function
    End Class

End Namespace

