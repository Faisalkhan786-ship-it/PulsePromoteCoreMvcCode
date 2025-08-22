const abi = [{ "inputs": [{ "internalType": "string", "name": "name", "type": "string" }, { "internalType": "string", "name": "symbol", "type": "string" }, { "internalType": "uint8", "name": "decimals", "type": "uint8" }, { "internalType": "uint256", "name": "cap", "type": "uint256" }, { "internalType": "uint256", "name": "initialBalance", "type": "uint256" }, { "internalType": "address payable", "name": "feeReceiver", "type": "address" }], "stateMutability": "payable", "type": "constructor" }, { "anonymous": false, "inputs": [{ "indexed": true, "internalType": "address", "name": "owner", "type": "address" }, { "indexed": true, "internalType": "address", "name": "spender", "type": "address" }, { "indexed": false, "internalType": "uint256", "name": "value", "type": "uint256" }], "name": "Approval", "type": "event" }, { "anonymous": false, "inputs": [], "name": "MintFinished", "type": "event" }, { "anonymous": false, "inputs": [{ "indexed": true, "internalType": "address", "name": "previousOwner", "type": "address" }, { "indexed": true, "internalType": "address", "name": "newOwner", "type": "address" }], "name": "OwnershipTransferred", "type": "event" }, { "anonymous": false, "inputs": [{ "indexed": true, "internalType": "address", "name": "from", "type": "address" }, { "indexed": true, "internalType": "address", "name": "to", "type": "address" }, { "indexed": false, "internalType": "uint256", "name": "value", "type": "uint256" }], "name": "Transfer", "type": "event" }, { "inputs": [{ "internalType": "address", "name": "owner", "type": "address" }, { "internalType": "address", "name": "spender", "type": "address" }], "name": "allowance", "outputs": [{ "internalType": "uint256", "name": "", "type": "uint256" }], "stateMutability": "view", "type": "function" }, { "inputs": [{ "internalType": "address", "name": "spender", "type": "address" }, { "internalType": "uint256", "name": "amount", "type": "uint256" }], "name": "approve", "outputs": [{ "internalType": "bool", "name": "", "type": "bool" }], "stateMutability": "nonpayable", "type": "function" }, { "inputs": [{ "internalType": "address", "name": "account", "type": "address" }], "name": "balanceOf", "outputs": [{ "internalType": "uint256", "name": "", "type": "uint256" }], "stateMutability": "view", "type": "function" }, { "inputs": [{ "internalType": "uint256", "name": "amount", "type": "uint256" }], "name": "burn", "outputs": [], "stateMutability": "nonpayable", "type": "function" }, { "inputs": [{ "internalType": "address", "name": "account", "type": "address" }, { "internalType": "uint256", "name": "amount", "type": "uint256" }], "name": "burnFrom", "outputs": [], "stateMutability": "nonpayable", "type": "function" }, { "inputs": [], "name": "cap", "outputs": [{ "internalType": "uint256", "name": "", "type": "uint256" }], "stateMutability": "view", "type": "function" }, { "inputs": [], "name": "decimals", "outputs": [{ "internalType": "uint8", "name": "", "type": "uint8" }], "stateMutability": "view", "type": "function" }, { "inputs": [{ "internalType": "address", "name": "spender", "type": "address" }, { "internalType": "uint256", "name": "subtractedValue", "type": "uint256" }], "name": "decreaseAllowance", "outputs": [{ "internalType": "bool", "name": "", "type": "bool" }], "stateMutability": "nonpayable", "type": "function" }, { "inputs": [], "name": "finishMinting", "outputs": [], "stateMutability": "nonpayable", "type": "function" }, { "inputs": [], "name": "getOwner", "outputs": [{ "internalType": "address", "name": "", "type": "address" }], "stateMutability": "view", "type": "function" }, { "inputs": [{ "internalType": "address", "name": "spender", "type": "address" }, { "internalType": "uint256", "name": "addedValue", "type": "uint256" }], "name": "increaseAllowance", "outputs": [{ "internalType": "bool", "name": "", "type": "bool" }], "stateMutability": "nonpayable", "type": "function" }, { "inputs": [{ "internalType": "address", "name": "account", "type": "address" }, { "internalType": "uint256", "name": "amount", "type": "uint256" }], "name": "mint", "outputs": [], "stateMutability": "nonpayable", "type": "function" }, { "inputs": [], "name": "mintingFinished", "outputs": [{ "internalType": "bool", "name": "", "type": "bool" }], "stateMutability": "view", "type": "function" }, { "inputs": [], "name": "name", "outputs": [{ "internalType": "string", "name": "", "type": "string" }], "stateMutability": "view", "type": "function" }, { "inputs": [], "name": "owner", "outputs": [{ "internalType": "address", "name": "", "type": "address" }], "stateMutability": "view", "type": "function" }, { "inputs": [], "name": "renounceOwnership", "outputs": [], "stateMutability": "nonpayable", "type": "function" }, { "inputs": [], "name": "symbol", "outputs": [{ "internalType": "string", "name": "", "type": "string" }], "stateMutability": "view", "type": "function" }, { "inputs": [], "name": "totalSupply", "outputs": [{ "internalType": "uint256", "name": "", "type": "uint256" }], "stateMutability": "view", "type": "function" }, { "inputs": [{ "internalType": "address", "name": "recipient", "type": "address" }, { "internalType": "uint256", "name": "amount", "type": "uint256" }], "name": "transfer", "outputs": [{ "internalType": "bool", "name": "", "type": "bool" }], "stateMutability": "nonpayable", "type": "function" }, { "inputs": [{ "internalType": "address", "name": "sender", "type": "address" }, { "internalType": "address", "name": "recipient", "type": "address" }, { "internalType": "uint256", "name": "amount", "type": "uint256" }], "name": "transferFrom", "outputs": [{ "internalType": "bool", "name": "", "type": "bool" }], "stateMutability": "nonpayable", "type": "function" }, { "inputs": [{ "internalType": "address", "name": "newOwner", "type": "address" }], "name": "transferOwnership", "outputs": [], "stateMutability": "nonpayable", "type": "function" }];

let network;
let contract_address = "0x40F75eD09c7Bc89Bf596cE0fF6FB2ff8D02aC019";
let connection;
let mainAccount;
let interval;
let interval2;
let hash1 = "";
let hash2 = "";
var checkReg = 0;
let Accounttype = "0";

window.addEventListener("load", () => {

    interval = setInterval(
        function checkConnection() {


            if (typeof web3 === "undefined") {
                connection = "Your wallet is not available";
                $("#lblMsg").html("Connecting your main wallet...");
            }
            else {
                connection = "Connected to main wallet.";
                console.log(connection);
                mainAccount = web3.eth.getAccounts(function (err, accounts) {
                    mainAccount = accounts[0];
                });
                //debugger;

              
               
            }

            web3.version.getNetwork((err, netId) => {

                if (netId == "56" || netId == "0x38") {
                    network = "mainnet";

                    
                    $("#lblconnectedWallet").html(mainAccount);
                     getBalanceOfAccount();
                }

                if (

                    navigator.userAgent.match(/Android/i)
                    || navigator.userAgent.match(/webOS/i)
                    || navigator.userAgent.match(/iPhone/i)
                    || navigator.userAgent.match(/iPad/i)
                    || navigator.userAgent.match(/iPod/i)
                    || navigator.userAgent.match(/BlackBerry/i)
                    || navigator.userAgent.match(/Windows Phone/i)

                ) {
                    network = "mainnet";

                }
                else {
                    switch (netId) {
                        case "1":
                            console.log("This is mainnet");
                            $("#network").html("This is mainnet");
                            Accounttype = "1";
                            network = "mainnet";

                            break;
                        case "56":
                            console.log("This is mainnet");
                            $("#network").html("This is mainnet");
                            Accounttype = "1";
                            network = "mainnet";

                            break;
                        case "2":
                            console.log("This is the deprecated Morden test network.");
                            $("#network").html(
                                "This is the deprecated Morden test network."
                            );
                            break;
                        case "3":
                            console.log("This is the ropsten test network.");
                            $("#network").html("This is the ropsten test network.");
                            network = "ropsten";
                            break;
                        case "4":
                            console.log("This is the Rinkeby test network.");
                            $("#network").html("This is the Rinkeby test network.");
                            network = "Rinkeby";
                            break;
                        case "42":
                            console.log("This is the Kovan test network.");
                            $("#network").html("This is the Kovan test network.");
                            network = "Kovan";
                            break;
                        default:
                            console.log("This is an unknown network.");
                            $("#network").html("This is the unknown test network.");
                    }
                }
            });
        }, 2000);
    if (window.ethereum) {
        window.web3 = new Web3(ethereum);
        try {
            ethereum.enable();
        } catch (error) {
        }
    }
});
function isLocked() {

    web3.eth.getAccounts(function (err, accounts) {

        if (err != null) {
            console.log(err);

        } else if (accounts.length === 0) {
            console.log("Wallet is locked");

        } else {
            console.log("Wallet is unlocked");

        }
    });
}


function fnApproveReq(a) {
    
    var RegNo = document.getElementById('hdnRegNo_' + a + '').value;
    var ReqId = document.getElementById('hdnReqId_' + a + '').value;
    var walletAddress = document.getElementById('hdnwalletadrs_' + a + '').value;
    var tokenAount = document.getElementById('hdnamount_' + a + '').value;

   
    if (tokenAount == "") {
        alert("Please enter Token Amount.");
        return;
    }

    if (Number.isNaN(tokenAount)) {
        alert("Plaese wait some time ,try again.");       
        return;
    }

    try {       
        if (network != "mainnet") {
            alert( "Please connect to main Wallet.");
            return;
        }
        var mainAccountcheck = mainAccount;
        if (mainAccount == "" || mainAccount == null || mainAccount == undefined) {

            alert("Please wait we are trying to connect your main wallet.");           
            return;
        }

        contract_address = contract_address;
        let contract = web3.eth.contract(abi).at(contract_address);

        const tokenDecimals = web3.toBigNumber(18);
        const tokenAmountToTransfer = web3.toBigNumber(tokenAount);
        const calculatedTransferValue = tokenAmountToTransfer.mul(web3.toBigNumber(10).pow(tokenDecimals));


        contract.transfer(walletAddress, calculatedTransferValue, {
            from: mainAccount,
        },
            function (error, result) {
                if (!error) {

                    ProcessToApproveWitReq(result, RegNo, ReqId,a)
                }
                else {
                    console.error(error);
                }
            });



    } catch (error) {
        console.log("sss", error);
    }
    return false;
}



function ProcessToApproveWitReq(result, RegNo, ReqId,a) {

    var objRegisterRequest = {};
    objRegisterRequest.regno = RegNo;

    objRegisterRequest.txn = result;
   
    objRegisterRequest.ReqId = ReqId;

    jQuery.ajax({
        //type: "POST",
        //url: "UsaAdmin/ProcessToApproveWitReq",
        //data: "{objRegisterRequest: " + JSON.stringify(objRegisterRequest) + "}",
        //contentType: "application/json; charset=utf-8",

        //dataType: "json",
        //async: false,

        type: "POST",
        url: "/UsaAdmin/ProcessToDepositTempToken",
        data: objRegisterRequest,
        contentType: "application/x-www-form-urlencoded",
        dataType: "json",
        success: function (Result) {
            
            var result = Result.d;
            if (result.status == 'success') {

                $("#btnBTPApprove_" + a + "").css("display", "block")

                alert("Your token withdrawal process  completed successfully.");
               // window.location.href = '/user/DepositToken';
            }
            else {

                alert("Some error to upgrade withdrawa token process ledger .");



            }
        },
        error: function (d) {

        }
    });
    return false;
}

function getBalanceOfAccount() {

    //web3.eth.getBalance(mainAccount, function (err, res) {

    //    //  var combine = Web3.utils.fromWei(res, 'ether'); //(res.c[0] * 1000 000 000 000 00) / 1000 000 000 000 000 000;
    //    var combine = web3.fromWei(res.c[0] * 100000000000000, "ether");

    //    $("#SpanEthBalance").html(combine);
    //    $("#SpanEthBalance").html(combine);
    //});
    let contract = web3.eth.contract(abi).at(contract_address);
    contract.balanceOf(mainAccount, function (err, res) {

        console.log(res);
        var combine = web3.fromWei(res.c[0] * 100000000000000, "ether");
        $("#lblavailableBalnce").html(combine);
       
    });
}










