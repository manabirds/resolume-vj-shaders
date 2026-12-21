/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric LED spectrum equalizer with peak hold.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uBarCount", "TYPE": "float", "DEFAULT": 18.0, "MIN": 8.0, "MAX": 32.0 }, { "NAME": "uSegments", "TYPE": "float", "DEFAULT": 20.0, "MIN": 8.0, "MAX": 40.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy.x, RENDERSIZE.xy.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    float xId = floor(abs(uv.x) * uBarCount);
    float audioFactor = mix(shapeAudio(uAudioLow), shapeAudio(uAudioHigh), xId / uBarCount);
    audioFactor += 0.3 * sin(t * 2.0 + xId * 0.5);
    
    float barHeight = 0.2 + 0.5 * clamp(audioFactor, 0.0, 1.0);
    
    vec2 gridUV = vec2(fract(abs(uv.x) * uBarCount) - 0.5, fract(uv.y * uSegments) - 0.5);
    float cellMask = (abs(gridUV.x) < 0.35 && abs(gridUV.y) < 0.35) ? 1.0 : 0.0;
    
    float yId = floor(uv.y * uSegments) / uSegments;
    float active = step(yId, barHeight) * step(0.0, uv.y);
    
    vec3 col = vec3(0.0);
    if (active > 0.5 && cellMask > 0.5) {
        if (yId > barHeight - 0.08) {
            col = vec3(1.0, 0.0, 0.8); // Peak magenta
        } else {
            col = mix(vec3(0.0, 0.8, 1.0), vec3(0.1, 0.3, 1.0), yId / barHeight);
        }
    }
    
    col *= smoothstep(1.15, 0.75, abs(uv.x));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
