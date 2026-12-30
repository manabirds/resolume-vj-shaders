/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "A hypnotic Op-Art optical illusion warps high-frequency geometric arcs through a spherical lens distortion field. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uBulge", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uArcFreq", "TYPE": "float", "DEFAULT": 15.0, "MIN": 5.0, "MAX": 40.0 }, { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    float r = length(uv);
    float bulgeFactor = 1.0 + uBulge * exp(-r * r * 4.0);
    vec2 warpedUv = uv * bulgeFactor;
    
    float pattern = sin(length(warpedUv) * uArcFreq - t * 4.0);
    float fw = fwidth(pattern);
    float arc = smoothstep(0.0, fw * 2.0, abs(pattern));
    
    vec3 col = vec3(0.9, 0.9, 1.0) * (1.0 - arc) * uGlow;
    col += vec3(0.1, 0.7, 1.0) * smoothstep(0.0, 1.0, r);
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
