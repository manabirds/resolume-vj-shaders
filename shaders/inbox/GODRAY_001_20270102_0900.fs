/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Slanted volumetric shafts of crepuscular light pierce down through rolling banks of layered haze from a lofty overhead slotted aperture spanning the full frame.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uRayDensity", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 }, { "NAME": "uAngle", "TYPE": "float", "DEFAULT": -0.4, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uHaze", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.8 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ]}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioFlash = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec2 p = uv + vec2(uAngle * uv.y, 0.0);
    float rays = sin(p.x * uRayDensity + t) * 0.5 + 0.5;
    rays *= smoothstep(0.6, -0.6, uv.y);
    
    vec3 col = vec3(0.05, 0.08, 0.15);
    vec3 rayColor = mix(vec3(0.0, 0.6, 1.0), vec3(1.0, 0.9, 0.7), 0.5 + 0.5 * sin(t));
    
    col += rayColor * rays * uHaze * (1.0 + audioFlash * 2.0);
    
    gl_FragColor = vec4(col, 1.0);
}
