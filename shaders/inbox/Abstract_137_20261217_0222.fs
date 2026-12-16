/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = (mod(TIME * speed, 8.0) / 8.0 + phase) * 6.2831853;
    vec2 loopVec = vec2(cos(t), sin(t));
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    vec2 p = uv * scale;
    float angle = r * twist + loopVec.x * 0.5;
    mat2 rot = mat2(cos(angle), -sin(angle), sin(angle), cos(angle));
    p = rot * p;
    
    float v = 0.0;
    vec2 pShift = p;
    for(float i = 1.0; i <= 6.0; i++) {
        if (i > complexity) break;
        pShift += vec2(sin(pShift.y * 1.5 + loopVec.y + i), cos(pShift.x * 1.5 + loopVec.x + i));
        v += sin(pShift.x + pShift.y + loopVec.x * i * 0.3) / i;
    }
    
    float colHue = fract(r * 0.3 + a / 6.2831853 + hueShift + sin(v) * 0.2);
    vec3 baseColor = hsv2rgb(vec3(colHue, 0.85, 0.9));
    
    vec3 finalCol = baseColor * (0.6 + 0.4 * sin(v * 3.0 + t));
    finalCol += vec3(glowIntensity * 0.3) / (abs(v) + 0.2);
    finalCol *= (1.0 + audioBass * 0.5);
    
    gl_FragColor = vec4(clamp(finalCol, 0.0, 1.0), 1.0);
}
