/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] High-voltage plasma tendrils fork asymmetrically from opposite diagonal corners across stark black emptiness, snapping through crisp fractal discharge paths as erratic dielectric breakdown pulses ignite razor-bright ionized forks and faint drifting corona halos.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 8.0 }, { "NAME": "uTightness", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 }, { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float noise(vec2 p) {
    return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float lp = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = lp * 6.2831853;
    float high = shapeAudio(audioHigh);
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    a += sin(t + r * 2.0) * 0.2;
    
    vec2 p = vec2(r * cos(a * uSymmetry), r * sin(a * uSymmetry)) * uScale;
    float n = 0.0;
    float amp = 0.5;
    for(int i=0; i<4; i++) {
        p += cos(p.yx + t * 0.5) * 0.4;
        n += abs(sin(p.x) * cos(p.y)) * amp;
        amp *= 0.5;
    }
    
    float arc = pow(clamp(1.0 - abs(n - 0.5) * uTightness, 0.0, 1.0), 3.0);
    arc += high * 0.5 * (1.0 - r);
    
    vec3 col = mix(vec3(0.1, 0.3, 0.9), vec3(0.9, 0.9, 1.0), arc) * arc * (1.0 + high);
    col = col / (1.0 + col);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? smoothstep(0.02, 0.08, luma) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
