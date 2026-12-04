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

    Public Class SecuredNativeLibraryHelperWrapper
        Inherits NativeLibraryHelperWrapper
        Public f_securedNativeLibraryInterface As SecuredNativeLibraryInterface
    

        Public Sub New(ByVal securedNativeLibraryInterface_ As SecuredNativeLibraryInterface)
            MyBase.New(securedNativeLibraryInterface_.getLibraryName())
        
        Me.f_securedNativeLibraryInterface = securedNativeLibraryInterface_
        End Sub
    

        Public Overridable Overloads Function unlock(ByVal abeClientInformation As AbeClientInformationInterface) As Boolean
        Return Me.f_securedNativeLibraryInterface.unlock(AbKeys.getInstance().getKey(abeClientInformation, Me.f_securedNativeLibraryInterface.getName()))
        End Function
    End Class

End Namespace

