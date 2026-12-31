/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Stepped annular glass prism rings ripple outward in precise geometric increments, refracting light through sharp sawtooth intensity profiles.", "INPUTS": [ { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.72 }, { "NAME": "uRingDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 28.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uSweepSpeed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.5 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float t = mod(TIME * uSweepSpeed, 8.0);
    
    float rings = fract(r * uRingDensity - t);
    float ringEdge = smoothstep(0.0, 0.1, rings) * smoothstep(0.3, 0.2, rings);
    
    if (r < uCenterGap) ringEdge = 0.0;
    
    vec3 col = vec3(0.2, 0.8, 1.0) * ringEdge;
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
