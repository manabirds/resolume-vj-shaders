/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Dynamic RGB chromatic split and neon cyber data streams on pure black background.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uGlitchIntensity", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float rand(vec2 co) {
    return fract(sin(dot(co.xy, vec2(12.9898, 78.233))) * 43758.5453);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    float audioKick = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    float slice = floor(uv.y * 20.0 + t * 10.0);
    float glitchOffset = (rand(vec2(slice, floor(t))) - 0.5) * uGlitchIntensity * (0.2 + audioKick);
    
    vec2 uvR = uv + vec2(glitchOffset + 0.01, 0.0);
    vec2 uvG = uv + vec2(glitchOffset, 0.0);
    vec2 uvB = uv + vec2(glitchOffset - 0.01, 0.0);
    
    float streamR = step(0.9, rand(floor(uvR * uScale + vec2(0.0, t * 4.0))));
    float streamG = step(0.9, rand(floor(uvG * uScale + vec2(0.0, t * 4.0))));
    float streamB = step(0.9, rand(floor(uvB * uScale + vec2(0.0, t * 4.0))));
    
    vec3 col = vec3(streamR, streamG, streamB) * vec3(1.0, 0.2, 0.8);
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
