/*{ "ISFVSN": "2.0", "TYPE": "FF_EFFECT", "DESCRIPTION": "Live input video undergoes aggressive chromatic aberration splitting, horizontal tearing, and kaleidoscopic folding for club VJ sets.", "INPUTS": [ { "NAME": "inputImage", "TYPE": "image" }, { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uSplitAmount", "TYPE": "float", "DEFAULT": 0.012, "MIN": 0.0, "MAX": 0.05 }, { "NAME": "uSegments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "uGlitchIntensity", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    vec2 centerUV = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    
    float r = length(centerUV);
    float theta = atan(centerUV.y, centerUV.x);
    float segmentAngle = 6.28318 / uSegments;
    theta = mod(theta, segmentAngle);
    theta = abs(theta - segmentAngle * 0.5);
    
    vec2 foldedUV = vec2(cos(theta), sin(theta)) * r + 0.5;
    
    float glitch = step(0.92, sin(t * 10.0 + foldedUV.y * 40.0)) * uGlitchIntensity;
    foldedUV.x += glitch * 0.05;
    
    vec2 split = vec2(uSplitAmount, 0.0);
    float rCol = IMG_NORM_PIXEL(inputImage, foldedUV + split).r;
    float gCol = IMG_NORM_PIXEL(inputImage, foldedUV).g;
    float bCol = IMG_NORM_PIXEL(inputImage, foldedUV - split).b;
    
    vec3 col = vec3(rCol, gCol, bCol);
    gl_FragColor = vec4(col, 1.0);
}
