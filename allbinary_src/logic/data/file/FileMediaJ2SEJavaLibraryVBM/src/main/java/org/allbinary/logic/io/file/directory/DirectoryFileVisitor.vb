' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2002 AllBinary 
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

    Public Class DirectoryFileVisitor
        Implements VisitorInterface, FileFilter
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function accept(ByVal arg0 As File) As Boolean
        Return JR.booleanValue((CObj(Me.visit(CObj(arg0)))))
        End Function
    

        Public Overridable Overloads Function visit(ByVal anyType As Object) As Object
        Dim file_ As File = CType(anyType, File)
        Dim index As Integer = 1
        Dim aFile As File = file_.getParentFile()
        Do While (JR.assign(aFile, aFile.getParentFile())) IsNot Nothing
            index += 1
        jcontinue1:
        Loop
        jbreak1:
        If file_.isDirectory() AndAlso (index < 5) Then
            Return True
        End If
        Return False
        End Function

        Private Function jimpl_VisitorInterface_visit_1(ByVal jp0 As Object) As Object Implements VisitorInterface.visit
            Return Me.visit(jp0)
        End Function

        Private Function jimpl_FileFilter_accept_1(ByVal jp0 As File) As Boolean Implements FileFilter.accept
            Return Me.accept(jp0)
        End Function
    End Class

End Namespace

