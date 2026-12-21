/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Volumetric crepuscular god rays piercing through atmospheric haze with audio flash.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uRayDensity", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 }, { "NAME": "uAngle", "TYPE": "float", "DEFAULT": -0.4, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uHaze", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.8 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy.x, RENDERSIZE.xy.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec2 lightPos = vec2(uAngle, 1.2);
    vec2 dir = uv - lightPos;
    float r = length(dir);
    float theta = atan(dir.y, dir.x);
    
    float rays = sin(theta * uRayDensity + t * 3.0 + tCircle.x * 2.0);
    rays = pow(clamp(rays * 0.5 + 0.5, 0.0, 1.0), 2.0);
    
    float falloff = 1.0 / (1.0 + r * uHaze * 2.0);
    float audioFlash = shapeAudio(uAudioLow);
    
    vec3 col = mix(vec3(0.05, 0.1, 0.3), vec3(0.0, 0.8, 1.0), rays * falloff);
    col += vec3(1.0, 0.9, 0.7) * audioFlash * falloff * 0.8;
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    gl_FragColor = vec4(col, 1.0);
}
