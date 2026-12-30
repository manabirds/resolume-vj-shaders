/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Stepped concentric Fresnel optical lighthouse lens rings with sawtooth annular prism refraction bands frame a dark center.", "INPUTS": [ { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.72 }, { "NAME": "uRingDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 28.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uSweepSpeed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.5 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSweepSpeed, 8.0) * 0.78539816;
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    // Sawtooth Fresnel annular prism rings
    float ringPhase = fract(r * uRingDensity - t);
    float prism = abs(ringPhase - 0.5) * 2.0;
    
    float sweep = sin(a * 2.0 + t) * 0.5 + 0.5;
    float rim = smoothstep(0.05, 0.0, abs(prism - 0.5)) * sweep;
    
    // Center logo safe gap mask
    float centerMask = smoothstep(uCenterGap - 0.03, uCenterGap + 0.03, r);
    
    vec3 col = vec3(0.0, 0.9, 1.0) * rim * centerMask;
    col += vec3(1.0, 0.4, 0.9) * rim * uDispersion * centerMask;
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
