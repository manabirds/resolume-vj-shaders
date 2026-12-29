/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uTeeth", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ], "DESCRIPTION": "An orbiting three-quarter view exposes interlocking armored reactor gears, slotted cooling louvers, and a pulsing containment heart sculpted by harsh moving metallic specular highlights." }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    vec2 tCircle = vec2(cos(t), sin(t));
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float audioVal = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    float gearAngle = theta + t * 1.5;
    float gearTeeth = sin(gearAngle * uTeeth) * 0.04;
    float gearDist = abs(r - (0.35 + gearTeeth) * uScale);
    
    float gear = 0.005 / (gearDist + 0.002);
    
    float coreDist = abs(r - 0.15);
    float core = 0.01 / (coreDist + 0.005) * (1.0 + audioVal * 2.0);
    
    vec3 col = vec3(0.0);
    col += vec3(0.2, 0.7, 1.0) * gear * uGlow;
    col += vec3(1.0, 0.5, 0.1) * core * uGlow;
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
