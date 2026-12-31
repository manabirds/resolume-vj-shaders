/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Viewed from a sweeping exterior orbit, armored interlocking gear rings and recoiling coolant pistons counter-rotate around a glowing pressurized reactor core etched with razor metallic rim lights.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uLightAngle", "TYPE": "float", "DEFAULT": 0.5, "MIN": -3.14, "MAX": 3.14 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 tCircle = vec2(cos(t), sin(t));
    float audioL = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float r = length(uv);
    float angle = atan(uv.y, uv.x);
    float gearTeeth = sin(angle * 16.0 + tCircle.x * 4.0) * 0.05;
    float coreDist = abs(r - (0.3 + gearTeeth));
    float coreGlow = smoothstep(0.08, 0.0, coreDist);
    float outerRing = smoothstep(0.03, 0.0, abs(r - 0.5));
    float blades = step(0.6, sin(angle * 8.0 - tCircle.y * 6.0));
    vec3 col = vec3(0.05, 0.6, 0.9) * coreGlow + vec3(0.9, 0.3, 0.1) * outerRing * blades;
    col *= (1.0 + audioL * 1.5) * uGlow;
    col = col / (1.0 + col);
    gl_FragColor = vec4(col, 1.0);
}
