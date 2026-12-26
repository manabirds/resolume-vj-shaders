/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Viewed through an extreme wide-angle stereographic projection, a breathing outer icosahedron and snapping inner octahedron curve across the lens with crisp depth-cued laser edges. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 2.0 }, { "NAME": "uRotSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 }, { "NAME": "uVertexFlare", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r2 = dot(uv, uv);
    vec2 warpedUv = uv * (1.0 + r2 * 0.3) * uScale;
    float t = TIME * uSpeed;
    float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    float d = length(warpedUv);
    
    float ring = abs(d - (0.5 + kick * 0.15));
    float wire = smoothstep(uLineWidth + 0.01, uLineWidth, ring);
    
    col += vec3(0.2, 0.9, 0.8) * wire * uGlow;
    col += vec3(1.0, 0.4, 0.2) * smoothstep(0.1, 0.0, abs(d - 0.3)) * (1.0 + kick * uVertexFlare);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
