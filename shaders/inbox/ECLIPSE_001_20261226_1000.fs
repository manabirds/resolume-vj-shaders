/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.1, "MAX": 0.5 }, { "NAME": "uSwirl", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uCorona", "TYPE": "float", "DEFAULT": 7.5, "MIN": 2.0, "MAX": 20.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ], "DESCRIPTION": "Gravitationally bent light from a shearing accretion disk wraps over and under a pitch-black event horizon as bright asymmetric crescent flares radiate into empty space." }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    vec2 tCircle = vec2(cos(t), sin(t));
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float audioVal = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float shiftedTheta = theta + uSwirl / max(r, 0.05) - t;
    float diskNoise = sin(shiftedTheta * 6.0 + r * 10.0) * 0.5 + 0.5;
    
    float coronaDist = abs(r - uRadius);
    float corona = exp(-coronaDist * uCorona) * (diskNoise + 0.5);
    corona *= (1.0 + audioVal * 1.5);
    
    vec3 col = vec3(0.0);
    col += vec3(0.0, 0.8, 1.0) * corona * 1.2;
    col += vec3(1.0, 0.8, 0.2) * corona * corona;
    
    float horizon = smoothstep(uRadius, uRadius + 0.02, r);
    col *= horizon;
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
