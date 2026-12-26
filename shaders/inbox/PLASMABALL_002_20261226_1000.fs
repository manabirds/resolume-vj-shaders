/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "High-voltage jagged electric streamers lash outward from a pulsing central electrode and snap along the inner rim of a glowing dielectric glass sphere in deep black. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uArcCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 }, { "NAME": "uTurbulence", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 }, { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.3, "MAX": 1.2 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0);
    
    float audioBoost = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 10; i++) {
        if (float(i) < uArcCount) {
            float id = float(i) * 1.618;
            float arcAngle = id * 6.2831853 / uArcCount;
            float noiseVal = sin(theta * 4.0 + t * 2.0 + id) * cos(r * 12.0 - t * 4.0);
            float distToArc = abs(mod(theta - arcAngle + 3.14159, 6.2831853) - 3.14159);
            float arc = smoothstep(0.15 + 0.1 * uTurbulence * audioBoost, 0.0, distToArc) * smoothstep(uRadius, 0.0, r);
            vec3 arcColor = mix(vec3(0.0, 0.9, 1.0), vec3(0.6, 0.2, 1.0), fract(id));
            col += arcColor * arc * (1.5 + 2.0 * audioBoost) / max(r, 0.05);
        }
    }
    
    float sphereRim = smoothstep(uRadius, uRadius - 0.02, r) * smoothstep(uRadius - 0.08, uRadius, r);
    col += vec3(0.8, 0.95, 1.0) * sphereRim * 2.0;
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
