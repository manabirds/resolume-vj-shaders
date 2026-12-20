/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Sci-Fi Mecha Reactor Core with counter-rotating gears and energy pulse", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uGears", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 }, { "NAME": "uCorePulse", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 } ] }*/
float sbox(vec2 p, vec2 b) {
    vec2 d = abs(p) - b;
    return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed * 0.15, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float audioBoost = pow(clamp(audioBass, 0.0, 1.0), 2.0);
    
    float gearAngle = theta * uGears + t * 2.0;
    float gearTeeth = 0.5 + 0.5 * cos(gearAngle);
    float gearRing = smoothstep(0.42, 0.45, r) * (1.0 - smoothstep(0.55, 0.58, r));
    float gearPattern = gearRing * (0.5 + 0.5 * gearTeeth);
    
    float innerGearAngle = theta * (uGears * 0.5) - t * 3.0;
    float innerTeeth = 0.5 + 0.5 * sin(innerGearAngle);
    float innerRing = smoothstep(0.25, 0.27, r) * (1.0 - smoothstep(0.35, 0.38, r));
    float innerPattern = innerRing * (0.4 + 0.6 * innerTeeth);
    
    float coreRadius = 0.15 + 0.05 * sin(t * 2.0) + 0.05 * audioBoost;
    float coreGlow = coreRadius / max(r, 0.001);
    coreGlow = pow(coreGlow, 1.5) * (uCorePulse + audioBoost);
    
    float turbineAngle = theta * 8.0 + t * 4.0;
    float turbine = abs(sin(turbineAngle)) * smoothstep(0.15, 0.4, r) * (1.0 - smoothstep(0.5, 0.55, r));
    
    vec3 col = vec3(0.0);
    vec3 orange = vec3(1.0, 0.4, 0.0);
    vec3 cyan = vec3(0.0, 0.9, 1.0);
    vec3 steel = vec3(0.1, 0.15, 0.25);
    
    col += steel * (gearRing + innerRing) * 0.5;
    col += orange * gearPattern * uGlow;
    col += cyan * innerPattern * uGlow;
    col += cyan * turbine * 0.8;
    col += orange * coreGlow;
    
    col *= smoothstep(0.8, 0.2, r);
    col = clamp(col, 0.0, 1.0);
    
    gl_FragColor = vec4(col, 1.0);
}
