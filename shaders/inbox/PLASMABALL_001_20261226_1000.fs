/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uArcCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 }, { "NAME": "uTurbulence", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 }, { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.3, "MAX": 1.2 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ], "DESCRIPTION": "Branching jagged electric filaments snap violently from a suspended central electrode to shimmering contact flares on an invisible glass shell against pure black space." }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    vec2 tCircle = vec2(cos(t), sin(t));
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    vec3 col = vec3(0.0);
    float audioVal = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    for (int i = 0; i < 10; i++) {
        if (float(i) >= uArcCount) continue;
        float angleOffset = float(i) * 0.628318 + tCircle.x * 0.2;
        float dAngle = abs(mod(theta - angleOffset + 3.14159, 6.2831853) - 3.14159);
        
        float noise = sin(r * 20.0 - t * 5.0 + float(i) * 1.5) * uTurbulence;
        float arcDist = dAngle * r + abs(noise) * 0.1;
        
        float glow = 0.01 / (arcDist + 0.005);
        glow *= smoothstep(uRadius, 0.0, r);
        
        vec3 arcColor = mix(vec3(0.0, 0.8, 1.0), vec3(0.6, 0.1, 1.0), float(i) / 10.0);
        col += arcColor * glow * (0.5 + audioVal);
    }
    
    float coreGlow = 0.02 / (r + 0.01);
    col += vec3(0.8, 0.9, 1.0) * coreGlow * (0.8 + audioVal);
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
