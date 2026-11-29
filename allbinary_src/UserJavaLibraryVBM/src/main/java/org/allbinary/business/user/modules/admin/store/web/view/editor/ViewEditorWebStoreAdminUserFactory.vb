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

    Public Class ViewEditorWebStoreAdminUserFactory
        Implements UserFactoryInterface
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getInstance() As UserInterface
        Return New ViewEditorWebStoreAdminUser()
        End Function
    

        Public Overridable Overloads Function getInstance(ByVal hashMap As HashMap) As UserInterface
        Return New ViewEditorWebStoreAdminUser(hashMap)
        End Function

        Private Function jimpl_UserFactoryInterface_getInstance_1(ByVal jp0 As HashMap) As UserInterface Implements UserFactoryInterface.getInstance
            Return Me.getInstance(jp0)
        End Function
    End Class

End Namespace

