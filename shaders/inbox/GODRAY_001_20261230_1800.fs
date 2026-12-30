/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Volumetric crepuscular god rays pierce through atmospheric smoke haze filling the full frame with sweeping shafts of illuminated dust.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uRayDensity", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 }, { "NAME": "uAngle", "TYPE": "float", "DEFAULT": -0.4, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uHaze", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.8 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float noise(vec2 p) {
    return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 10.0);
    float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

    vec2 center = vec2(uAngle * 1.5, 1.2);
    vec2 d = uv - center;
    float r = length(d);
    float theta = atan(d.y, d.x);

    float rays = sin(theta * uRayDensity + t + noise(uv * 5.0) * 0.5);
    rays = pow(abs(rays), 2.0) * uHaze;
    
    float falloff = 1.0 / (1.0 + r * r * 2.0);
    float luma = rays * falloff * (1.0 + audio * 1.5);

    vec3 col = luma * mix(vec3(0.05, 0.3, 0.8), vec3(0.8, 0.9, 1.0), r);
    col = col / (1.0 + col);

    gl_FragColor = vec4(col, 1.0);
}
