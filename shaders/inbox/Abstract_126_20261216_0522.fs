/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "complexity", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "twist", "TYPE": "float", "DEFAULT": 1.5, "MIN": -3.0, "MAX": 3.0 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] } ] }*/
vec3 palette(float t, vec3 c) {
    vec3 a = vec3(0.5, 0.5, 0.5);
    vec3 b = vec3(0.5, 0.5, 0.5);
    vec3 d = vec3(0.2, 0.4, 0.6) + c;
    return a + b * cos(6.28318 * (d * t + vec3(0.0, 0.33, 0.67)));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy, RENDERSIZE.xy);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    float ct = cos(t) * 0.2;
    float st = sin(t) * 0.2;
    vec2 tCircle = vec2(ct, st);
    
    uv *= scale;
    float r = length(uv);
    float a = atan(uv.y, uv.x) + tCircle.x * twist + r * 0.5;
    
    vec2 p = vec2(r * cos(a), r * sin(a)) + tCircle;
    
    vec3 finalColor = vec3(0.0);
    for (float i = 1.0; i < 4.0; i++) {
        p = fract(p * 1.2) - 0.5;
        float dVal = length(p) * exp(-length(uv));
        vec3 col = palette(length(uv) + i * 0.3 + hueShift, primaryColor.rgb);
        dVal = sin(dVal * complexity + t * 2.0) / 8.0;
        dVal = abs(dVal);
        dVal = pow(0.01 / dVal, 1.2);
        finalColor += col * dVal;
    }
    
    float audioBoost = 1.0 + audioBass * 0.4 + audioMed * 0.2;
    finalColor *= glowIntensity * audioBoost;
    gl_FragColor = vec4(clamp(finalColor, 0.0, 1.0), 1.0);
}
