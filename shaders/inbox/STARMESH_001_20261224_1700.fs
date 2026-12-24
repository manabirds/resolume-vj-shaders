/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Sacred-geometry star polygon wireframe lattice with logo safe zone", "TYPE": "FF_SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.35, "MAX": 0.8 }, { "NAME": "uVertices", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 }, { "NAME": "uChordStep", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    
    float r = length(uv);
    if (r < uCenterGap) {
        gl_FragColor = vec4(0.0, 0.0, 0.0, 0.0);
        return;
    }
    
    float theta = atan(uv.y, uv.x) + t * 0.2;
    float sector = 6.2831853 / uVertices;
    float a = mod(theta, sector) - sector * 0.5;
    
    float d = abs(r * cos(a) - 0.5 * uScale);
    float lineShape = 1.0 - smoothstep(0.00, fwidth(d) + 0.005, d);
    
    float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float intensity = lineShape * (1.0 + audioKick * 2.0);
    
    vec3 col = vec3(0.0, 0.8, 1.0) * intensity * uGlow;
    col += vec3(0.6, 0.2, 1.0) * (1.0 - r) * intensity;
    
    float luma = max(col.r, max(col.g, col.b));
    col = col / (1.0 + col);
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
