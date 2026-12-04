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

    Public Class SubDirectory
        Public f_directory As Directory
        Public Shared f_instance As SubDirectory

        Shared Sub New()
            SubDirectory.f_instance = New SubDirectory()
        End Sub

        Private Sub jfields_SubDirectory()
            Me.f_directory = Directory.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As SubDirectory
        Return SubDirectory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_SubDirectory()
        End Sub
    

        Public Overridable Overloads Function search(ByVal fileFilter As FileFilter, ByVal file_ As AbFile) As BasicArrayList
        Return Me.f_directory.search(fileFilter, file_, True)
        End Function
    

        Public Overridable Overloads Function search(ByVal file_ As AbFile) As BasicArrayList
        Return Me.f_directory.search(file_, True)
        End Function
    

        Public Overridable Overloads Function search(ByVal searchValue As String, ByVal file_ As AbFile) As BasicArrayList
        Return Me.f_directory.search(searchValue, file_, True)
        End Function
    

        Public Overridable Overloads Function search(ByVal level As Integer, ByVal file_ As AbFile) As BasicArrayList
        Return Me.f_directory.search(level, file_, True)
        End Function
    

        Public Shared Overloads Function toString(ByVal files As BasicArrayList) As String
        Dim stringBuffer As StringMaker = New StringMaker()
        Dim NEW_LINE As String = CommonSeps.getInstance().f_NEW_LINE
        Dim size As Integer = files.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim file_ As AbFile = CType(files.[get](index), AbFile)
            stringBuffer.append(file_.getPath())
            stringBuffer.append(NEW_LINE)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

