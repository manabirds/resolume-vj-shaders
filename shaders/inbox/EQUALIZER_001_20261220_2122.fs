/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric LED spectrum equalizer with peak hold", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uBarCount", "TYPE": "float", "DEFAULT": 18.0, "MIN": 8.0, "MAX": 32.0 }, { "NAME": "uSegments", "TYPE": "float", "DEFAULT": 20.0, "MIN": 8.0, "MAX": 40.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed * 0.2, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    
    float xCoord = abs(uv.x);
    float barIndex = floor(xCoord * uBarCount);
    float barID = barIndex / uBarCount;
    
    float audioEnv = mix(audioBass, uAudioLow, 0.5);
    float midEnv = mix(audioMed, uAudioMid, 0.5);
    float highEnv = mix(audioHigh, uAudioHigh, 0.5);
    
    float bandPower = mix(audioEnv, highEnv, barID);
    bandPower += 0.3 * sin(t + barID * 6.283);
    
    float height = 0.2 + 0.6 * pow(clamp(bandPower, 0.0, 1.0), 2.0);
    
    vec2 gridUV = vec2(fract(xCoord * uBarCount), uv.y * 2.0);
    float segY = floor(gridUV.y * uSegments) / uSegments;
    
    float cell = 0.0;
    if (gridUV.y >= -0.8 && gridUV.y <= height * 1.2) {
        if (segY < height) {
            cell = 1.0;
        }
    }
    
    float cellMask = step(0.1, gridUV.x) * (1.0 - step(0.9, gridUV.x)) * step(0.1, fract(gridUV.y * uSegments));
    float luma = cell * cellMask;
    luma = smoothstep(0.02, 0.08, luma);
    
    vec3 col = vec3(0.0);
    vec3 cyan = vec3(0.0, 0.9, 1.0);
    vec3 cobalt = vec3(0.0, 0.3, 0.9);
    vec3 magenta = vec3(1.0, 0.0, 0.8);
    vec3 white = vec3(1.0);
    
    if (segY > height * 0.85) {
        col = magenta * luma;
    } else if (segY > height * 0.5) {
        col = white * luma;
    } else {
        col = mix(cobalt, cyan, segY / max(height, 0.01)) * luma;
    }
    
    col *= smoothstep(1.15, 0.75, abs(uv.x));
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
