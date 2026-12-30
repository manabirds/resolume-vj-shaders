/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A transparent sacred epitrochoid nested curve halo displays thin-film iridescent glow while preserving a guaranteed center logo safe zone.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.75 }, { "NAME": "uHarmonicRatio", "TYPE": "float", "DEFAULT": 5.0, "MIN": 3.0, "MAX": 11.0 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    // Epitrochoid parametric approximation
    float curve = sin(a * uHarmonicRatio + t) * 0.15 + cos(a * 3.0 - t * 0.5) * 0.1;
    float targetR = 0.55 + curve;
    float dist = abs(r - targetR);
    
    float pattern = smoothstep(0.015, 0.0, dist) * uGlow;
    
    // Guaranteed center logo safe zone mask
    float centerMask = smoothstep(uCenterGap - 0.02, uCenterGap + 0.02, r);
    
    vec3 tint = 0.5 + 0.5 * cos(t + vec3(0.0, 2.0, 4.0) + r * 3.0);
    vec3 col = tint * pattern * centerMask * (1.0 + uAudioGain * 0.5);
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
