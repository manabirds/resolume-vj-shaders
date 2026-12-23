/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "CATEGORIES": [ "Mecha", "SciFi" ], "DESCRIPTION": "Sci-Fi Mecha Reactor Core with 2.5D normal lighting and gear systems for Layer 3.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uGears", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 }, { "NAME": "uCoreGlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * 3.14159265 / 8.0);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float gearAngle = theta + t;
    float teeth = cos(gearAngle * uGears);
    float gearRing = smoothstep(0.35, 0.38, r) * smoothstep(0.55, 0.52, r);
    float gear = gearRing * clamp(teeth * 2.0 + 0.5, 0.0, 1.0);
    
    float innerRing = smoothstep(0.25, 0.24, r) - smoothstep(0.24, 0.23, r);
    float core = smoothstep(0.2, 0.0, r) * (1.0 + audio * 2.0);
    
    float blades = cos(theta * 6.0 - t * 2.0);
    float turbine = smoothstep(0.22, 0.21, r) * smoothstep(0.05, 0.06, r) * clamp(blades * 1.5, 0.0, 1.0);
    
    vec3 col = vec3(0.0);
    col += vec3(0.1, 0.8, 1.0) * gear * 1.2;
    col += vec3(0.9, 0.2, 0.4) * innerRing * 2.0;
    col += vec3(0.2, 1.0, 0.8) * turbine * 1.5;
    col += vec3(0.8, 0.9, 1.0) * core * uCoreGlow;
    
    float luma = max(col.r, max(col.g, col.b));
    float alpha = clamp(luma * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
