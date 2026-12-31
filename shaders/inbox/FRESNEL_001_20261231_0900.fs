/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Stepped concentric Fresnel lens rings cut crisp sawtooth refraction bands around a dark circular logo zone, catching sweeping optical highlights along every derivative-smoothed ridge.", "INPUTS": [ { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.72 }, { "NAME": "uRingDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 28.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uSweepSpeed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.5 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSweepSpeed, 8.0) * 0.785398;
    
    if (r < uCenterGap) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    float fR = (r - uCenterGap) * uRingDensity;
    float sawtooth = fract(fR);
    float edge = fwidth(fR);
    float ringLine = smoothstep(0.0, edge * 2.0, sawtooth) * smoothstep(1.0, 1.0 - edge * 2.0, sawtooth);
    
    float sweep = smoothstep(0.0, 1.5, cos(theta - t));
    float prism = abs(sawtooth - 0.5) * 2.0;
    
    vec3 col = vec3(
        smoothstep(0.1, 0.0, abs(sawtooth - 0.3)),
        smoothstep(0.1, 0.0, abs(sawtooth - 0.5)),
        smoothstep(0.1, 0.0, abs(sawtooth - 0.7))
    ) * sweep * (2.0 - prism * uDispersion);
    
    col *= (1.0 / (r * r + 0.2));
    col = col / (1.0 + col);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) * smoothstep(0.02, 0.08, luma);
    
    gl_FragColor = vec4(col, alpha);
}
