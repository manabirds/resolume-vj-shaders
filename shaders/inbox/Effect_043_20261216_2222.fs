/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "inputImage", "TYPE": "image" }, { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "zoomAmount", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "segments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 } ] }*/
mat2 rot(float a) {
    float s = sin(a), c = cos(a);
    return mat2(c, -s, s, c);
}

void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    vec2 centerUV = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    float bassPulse = audioBass * 0.3 * zoomAmount;
    
    // Kaleidoscopic transform
    float r = length(centerUV);
    float a = atan(centerUV.y, centerUV.x);
    float seg = 6.2831853 / floor(segments);
    a = mod(a, seg);
    a = abs(a - seg * 0.5);
    
    vec2 p = vec2(cos(a), sin(a)) * r;
    p *= rot(sin(t) * 0.5);
    
    // Zoom with audio react
    vec2 sampleUV = 0.5 + p * (1.0 + bassPulse - r * 0.2);
    
    // Glitch line displacement
    float lineGlitch = step(0.95, sin(gl_FragCoord.y * 0.1 + t * 10.0)) * glitchIntensity * 0.05;
    sampleUV.x += lineGlitch;
    
    // RGB Chromatic Aberration Split
    float split = (0.01 + audioHigh * 0.02) * glitchIntensity;
    vec4 colR = IMG_NORM_PIXEL(inputImage, clamp(sampleUV + vec2(split, 0.0), 0.0, 1.0));
    vec4 colG = IMG_NORM_PIXEL(inputImage, clamp(sampleUV, 0.0, 1.0));
    vec4 colB = IMG_NORM_PIXEL(inputImage, clamp(sampleUV - vec2(split, 0.0), 0.0, 1.0));
    
    vec4 finalCol = vec4(colR.r, colG.g, colB.b, 1.0);
    
    // Hue shift processing
    if (hueShift > 0.001) {
        vec3 yiq;
        const mat3 rgb2yiq = mat3(0.299, 0.587, 0.114, 0.595716, -0.274453, -0.321263, 0.211456, -0.522591, 0.311135);
        const mat3 yiq2rgb = mat3(1.0, 0.9563, 0.6210, 1.0, -0.2721, -0.6474, 1.0, -1.1070, 1.7046);
        yiq = rgb2yiq * finalCol.rgb;
        float angle = hueShift * 6.2831853;
        float cb = yiq.y * cos(angle) - yiq.z * sin(angle);
        float cg = yiq.y * sin(angle) + yiq.z * cos(angle);
        finalCol.rgb = clamp(yiq2rgb * vec3(yiq.x, cb, cg), 0.0, 1.0);
    }
    
    gl_FragColor = finalCol;
}
