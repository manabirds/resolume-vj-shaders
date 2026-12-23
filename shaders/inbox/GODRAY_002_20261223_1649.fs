/*{ "ISFVSN": "2.0", "TYPE": "ISFSOURCE", "DESCRIPTION": "Full-frame immersive volumetric crepuscular god rays piercing through atmospheric haze.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uRayDensity", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 }, { "NAME": "uAngle", "TYPE": "float", "DEFAULT": -0.4, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uHaze", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.8 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
#define PI 3.14159265359

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
    
    float audioL = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec2 lightPos = vec2(uAngle, 1.2);
    vec2 dir = uv - lightPos;
    float r = length(dir);
    float theta = atan(dir.y, dir.x);
    
    float rays = sin(theta * uRayDensity + t * 2.0) * 0.5 + 0.5;
    rays *= cos(theta * 2.0 - t);
    
    float hazeNoise = sin(uv.x * 5.0 + t) * cos(uv.y * 5.0 - t) * uHaze;
    
    float beam = rays / (r + 0.2) * (1.0 + hazeNoise * 0.3);
    beam *= (1.0 + audioL * 2.0);
    
    vec3 col = mix(vec3(0.02, 0.05, 0.15), vec3(0.0, 0.8, 1.0), beam * 0.6);
    col += vec3(1.0, 0.9, 0.8) * beam * 0.2;
    
    gl_FragColor = vec4(col, 1.0);
}
