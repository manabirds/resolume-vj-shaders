/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Powerful volumetric light shafts pierce through rolling atmospheric smoke, casting dramatic crepuscular beams across the full frame.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uRayDensity", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 }, { "NAME": "uAngle", "TYPE": "float", "DEFAULT": -0.4, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uHaze", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.8 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec2 lightPos = vec2(uAngle * 1.2, 1.5);
    vec2 p = uv - lightPos;
    float r = length(p);
    float theta = atan(p.y, p.x);
    
    float rays = 0.5 + 0.5 * sin(theta * uRayDensity + t + sin(r * 3.0 - t * 0.5) * 2.0);
    rays = pow(rays, 2.0);
    
    float hazeNoise = 0.5 + 0.5 * sin(uv.x * 4.0 + uv.y * 3.0 + t * 0.8);
    float volumetric = rays * (1.0 - smoothstep(0.1, 1.5, r)) * (hazeNoise * uHaze);
    
    vec3 col = vec3(0.0);
    vec3 beamTint = mix(vec3(0.1, 0.4, 0.9), vec3(0.9, 0.8, 0.6), 0.5 + 0.5 * sin(theta));
    
    col = beamTint * volumetric * (1.2 + 2.0 * audioBoost);
    col = col / (col + vec3(1.0));
    
    gl_FragColor = vec4(col, 1.0);
}
