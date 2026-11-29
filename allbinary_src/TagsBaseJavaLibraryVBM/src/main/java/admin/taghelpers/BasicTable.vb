' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class BasicTable
        Implements BasicTableInterface
        Public f_commonStrings As CommonStrings

        Public Sub New()
            Me.jfields_BasicTable()
        End Sub

        Private Sub jfields_BasicTable()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Overridable Overloads Function drop() As String
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function create() As String
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function restore() As String
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function backup() As String
        Throw JR.toThrow(New JRuntimeException())
        End Function

        Private Function jimpl_BasicTableInterface_drop_1() As String Implements BasicTableInterface.drop
            Return Me.drop()
        End Function

        Private Function jimpl_BasicTableInterface_create_2() As String Implements BasicTableInterface.create
            Return Me.create()
        End Function

        Private Function jimpl_BasicTableInterface_restore_3() As String Implements BasicTableInterface.restore
            Return Me.restore()
        End Function

        Private Function jimpl_BasicTableInterface_backup_4() As String Implements BasicTableInterface.backup
            Return Me.backup()
        End Function
    End Class

End Namespace

