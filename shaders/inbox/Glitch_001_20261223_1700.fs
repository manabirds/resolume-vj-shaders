/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Layer 3 Overlay / Blend: Add or Screen - Neon cyber data-streams and chromatic split waves.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 10.0, "MIN": 2.0, "MAX": 30.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float hash(vec2 p) { return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453123); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float slice = floor(uv.y * uDensity + t * 5.0);
    float shift = (hash(vec2(slice, floor(t))) - 0.5) * 0.2 * (1.0 + audioBoost);
    
    vec2 uvR = uv + vec2(shift + 0.01, 0.0);
    vec2 uvG = uv + vec2(shift, 0.0);
    vec2 uvB = uv + vec2(shift - 0.01, 0.0);
    
    float r = smoothstep(0.4, 0.38, abs(fract(uvR.x * 5.0 + t) - 0.5));
    float g = smoothstep(0.4, 0.38, abs(fract(uvG.x * 5.0 + t) - 0.5));
    float b = smoothstep(0.4, 0.38, abs(fract(uvB.x * 5.0 + t) - 0.5));
    
    vec3 col = vec3(r, g, b) * step(abs(uv.y), 0.6);
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col = (1.0 - exp(-col * 1.3));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
