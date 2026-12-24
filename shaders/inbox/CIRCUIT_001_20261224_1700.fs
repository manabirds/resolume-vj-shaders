/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Procedural PCB circuit trace and data pulse overlay", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.05 }, { "NAME": "uTraceDensity", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 }, { "NAME": "uPacketRate", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 4.0 }, { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 0.7 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = abs((gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y));
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    vec2 gridUV = uv * uScale;
    vec2 id = floor(gridUV);
    vec2 f = fract(gridUV) - 0.5;
    
    float d = min(abs(f.x), abs(f.y));
    float traceMask = smoothstep(uGlow, 0.0, d);
    
    float cellHash = fract(sin(dot(id, vec2(12.9898, 78.233))) * 43758.5453);
    float packetPhase = fract(cellHash + t * uPacketRate * (1.0 + 2.0 * shapeAudio(uAudioLow)));
    float packet = smoothstep(0.1, 0.0, abs(f.x - (packetPhase - 0.5)));
    
    vec3 col = vec3(0.0);
    vec3 traceCol = mix(vec3(0.0, 0.7, 1.0), vec3(1.0, 0.1, 0.8), cellHash);
    
    col += traceCol * traceMask * 0.8;
    col += vec3(1.0, 1.0, 1.0) * packet * traceMask * 2.0;
    
    col *= (1.0 - smoothstep(0.0, uCenterDim, length(uv)));
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
