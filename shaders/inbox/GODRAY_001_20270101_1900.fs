/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Volumetric light shafts pierce through cascading atmospheric vapor haze across the entire frame.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uRayDensity", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 }, { "NAME": "uAngle", "TYPE": "float", "DEFAULT": -0.4, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uHaze", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.8 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    vec2 p = uv;
    p.x += uAngle * p.y;
    float theta = atan(p.x, p.y - 0.8);
    float r = length(p - vec2(0.0, 0.8));
    
    float rays = sin(theta * uRayDensity + t * 2.0) * 0.5 + 0.5;
    rays *= sin(theta * (uRayDensity * 0.5) - t * 1.5) * 0.5 + 0.5;
    
    float hazeNoise = sin(p.x * 5.0 + t) * cos(p.y * 5.0 - t) * 0.5 + 0.5;
    float volume = rays * (1.0 - clamp(r * 0.6, 0.0, 1.0)) * (hazeNoise * uHaze + 0.5);
    
    float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    volume += audioKick * 0.4 * (1.0 - r);
    
    vec3 col = mix(vec3(0.05, 0.02, 0.15), vec3(0.0, 0.5, 0.8), volume);
    col = mix(col, vec3(0.9, 0.95, 1.0), pow(volume, 3.0));
    
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
