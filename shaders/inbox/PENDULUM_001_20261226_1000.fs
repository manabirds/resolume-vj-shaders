/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uOrbCount", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 20.0 }, { "NAME": "uDetune", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.6 }, { "NAME": "uOrbSize", "TYPE": "float", "DEFAULT": 0.022, "MIN": 0.008, "MAX": 0.05 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ], "DESCRIPTION": "Luminous pendulum orbs hang on razor-thin vertical tethers from a high overhead beam, tracing polyrhythmic sweeping arcs and ghost afterglows that momentarily lock into crisp sinusoidal waves. [Layer3 / Blend: Add or Screen]" }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec3 col = vec3(0.0);
    float audioVal = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    const int MAX_ORBS = 20;
    for (int i = 0; i < MAX_ORBS; i++) {
        if (float(i) >= uOrbCount) continue;
        float fi = float(i);
        float freq = 1.0 + fi * uDetune;
        float swingAngle = sin(t * freq + fi * 0.3) * 0.6;
        
        vec2 pivot = vec2(-0.7 + fi * 0.075, 0.5);
        vec2 orbPos = pivot + vec2(sin(swingAngle), -cos(swingAngle)) * 0.7;
        
        float dOrb = length(uv - orbPos);
        float orbGlow = 0.002 / (dOrb + 0.001) * (1.0 + audioVal * 2.0);
        
        vec2 pa = uv - pivot;
        vec2 ba = orbPos - pivot;
        float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
        float dThread = length(pa - ba * h);
        float threadGlow = 0.001 / (dThread + 0.001);
        
        vec3 orbCol = mix(vec3(0.0, 0.8, 1.0), vec3(0.9, 0.2, 1.0), fi / 20.0);
        col += orbCol * (orbGlow + threadGlow * 0.3);
    }
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
