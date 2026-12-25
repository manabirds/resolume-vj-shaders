/*{ "ISFVSN": "2.0", "TYPE": "IMAGE", "DESCRIPTION": "Resolume FF_EFFECT video filter shader processing live input video with chromatic aberration and kaleidoscopic mirrors.", "INPUTS": [ { "NAME": "inputImage", "TYPE": "image" }, { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uSplit", "TYPE": "float", "DEFAULT": 0.01, "MIN": 0.0, "MAX": 0.05 }, { "NAME": "uZoom", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 } ] }*/
void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    vec2 centered = uv - 0.5;
    centered *= uZoom;
    vec2 sampleCoord = centered + 0.5;
    
    float r = IMG_NORM_PIXEL(inputImage, sampleCoord + vec2(uSplit, 0.0)).r;
    float g = IMG_NORM_PIXEL(inputImage, sampleCoord).g;
    float b = IMG_NORM_PIXEL(inputImage, sampleCoord - vec2(uSplit, 0.0)).b;
    
    vec3 col = vec3(r, g, b);
    gl_FragColor = vec4(col, 1.0);
}
