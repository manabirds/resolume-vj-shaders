/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric LED spectrum equalizer bars with audio band mapping and peak cells.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uBarCount", "TYPE": "float", "DEFAULT": 18.0, "MIN": 8.0, "MAX": 32.0 }, { "NAME": "uSegments", "TYPE": "float", "DEFAULT": 20.0, "MIN": 8.0, "MAX": 40.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0;
    float tCirc = t * 6.2831853;
    
    float xCoord = abs(uv.x);
    float barId = floor(xCoord * uBarCount);
    
    float audioL = shapeAudio(uAudioLow);
    float audioM = shapeAudio(uAudioMid);
    float audioH = shapeAudio(uAudioHigh);
    
    float barHeight = 0.2 + 0.5 * sin(barId * 0.5 + tCirc);
    if (barId < 3.0) barHeight += audioL * 0.8;
    else if (barId < 10.0) barHeight += audioM * 0.7;
    else barHeight += audioH * 0.6;
    
    float segId = floor(uv.y * uSegments + uSegments * 0.5);
    float segMask = step(segId / uSegments, barHeight) * step(0.0, uv.y + 0.5);
    
    vec3 col = vec3(0.0);
    if (segMask > 0.0) {
        vec3 barCol = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.2, 0.8), segId / uSegments);
        col = barCol;
    }
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma) * smoothstep(1.15, 0.75, xCoord);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
