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

    Public Class VisitorFileFilter
        Implements FileFilter
        Public f_booleanVisitorInterface As VisitorInterface
    

        Public Sub New(ByVal booleanVisitorInterface As VisitorInterface)
        Me.f_booleanVisitorInterface = booleanVisitorInterface
        End Sub
    

        Public Overridable Overloads Function accept(ByVal file_ As File) As Boolean
        Dim abFile_ As AbFile = FileWrapperUtil.wrapFile(file_)
        Dim isFileAcceptable As Boolean = JR.booleanValue((CObj(Me.f_booleanVisitorInterface.visit(abFile_))))
        Return isFileAcceptable OrElse file_.isDirectory()
        End Function
    

        Public Overridable Overloads Function accept(ByVal file_ As AbFile) As Boolean
        Dim isFileAcceptable As Boolean = JR.booleanValue((CObj(Me.f_booleanVisitorInterface.visit(file_))))
        Return isFileAcceptable OrElse file_.isDirectory()
        End Function

        Private Function jimpl_FileFilter_accept_1(ByVal jp0 As File) As Boolean Implements FileFilter.accept
            Return Me.accept(jp0)
        End Function
    End Class

End Namespace

