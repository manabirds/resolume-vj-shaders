/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uComplexity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 }, { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ], "DESCRIPTION": "Concentric dodecagonal sacred-geometry vaults fold inward down a logarithmic kaleidoscopic tunnel lit by crisp wireframe edges and orbiting nodal flares." }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    vec2 tCircle = vec2(cos(t), sin(t));
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float audioVal = pow(clamp(uAudioBass, 0.0, 1.0), 2.5);
    
    float segmentAngle = 6.2831853 / 12.0;
    float sector = mod(theta + t * 0.2, segmentAngle) - segmentAngle * 0.5;
    vec2 p = vec2(sin(sector), cos(sector)) * r;
    
    vec3 col = vec3(0.0);
    
    for (int i = 1; i <= 6; ++i) {
        float fi = float(i);
        float zoom = fract(r * uComplexity * 0.2 - t * 0.5 + fi * 0.16);
        float ringDist = abs(zoom - 0.5);
        
        float wire = 0.004 / (ringDist + 0.002);
        wire *= (1.0 + audioVal);
        
        vec3 ringCol = mix(vec3(0.1, 0.9, 1.0), vec3(1.0, 0.4, 0.8), fi / 6.0);
        col += ringCol * wire * uGlow;
    }
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
