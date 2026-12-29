/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "High-contrast geometric arc bands warp dynamically across a centered spherical bulge in pitch-black space, creating a hypnotic kinetic Op-Art illusion. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 2.0 }, { "NAME": "uBulge", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uArcFreq", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 30.0 }, { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.1, "MIN": 0.0, "MAX": 0.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * 0.785398, 8.0);
    float audioL = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float r = length(uv);
    float rBulge = r * (1.0 + uBulge * max(0.0, 1.0 - r * 2.0) * (1.0 + 0.5 * audioL));
    float theta = atan(uv.y, uv.x);
    
    float wave = sin(rBulge * uArcFreq - t * 4.0 + theta * 3.0);
    float pattern = smoothstep(0.4, 0.5, abs(wave));
    
    vec3 col = vec3(0.9, 0.95, 1.0) * pattern * uGlow;
    col += vec3(0.0, 0.5, 0.9) * smoothstep(0.2, 0.0, abs(wave - 0.5));
    
    col *= smoothstep(uCenterDim, uCenterDim + 0.3, r);
    col = (1.0 - exp(-col * 1.3));
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
