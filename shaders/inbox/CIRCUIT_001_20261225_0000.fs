/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Procedural PCB circuit trace network with synchronized data pulses.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.004, "MAX": 0.05 }, { "NAME": "uTraceDensity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "uPacketRate", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 5.0 }, { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 0.8 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * 3.14159265 / 8.0);
    
    vec2 gv = fract(uv * uTraceDensity) - 0.5;
    vec2 id = floor(uv * uTraceDensity);
    float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float dX = abs(gv.y) * step(0.4, abs(gv.x));
    float dY = abs(gv.x) * step(0.4, abs(gv.y));
    float trace = min(dX, dY);
    
    float cellHash = fract(sin(dot(id, vec2(12.9898, 78.233))) * 43758.5453);
    float packet = smoothstep(0.1, 0.0, abs(fract(cellHash * 10.0 + t * uPacketRate) - 0.5));
    
    float safeMask = smoothstep(uCenterDim, uCenterDim + 0.2, length(uv));
    
    float intensity = (smoothstep(0.03, 0.0, trace) + packet * (1.0 + audio * 3.0)) * (uGlow * 15.0) * safeMask;
    vec3 col = vec3(0.0, 0.9, 1.0) * intensity + vec3(0.8, 0.1, 0.9) * packet * 0.5;
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    col = (1.0 - exp(-col * 1.3));
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
