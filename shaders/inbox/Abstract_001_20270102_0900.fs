/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "High-velocity curl advection twists saturated ribbons of electric cyan, vivid magenta, and solar amber deep into an off-axis plunging funnel that churns relentlessly edge to edge with intense tonal contrast.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "glow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 6.28 }, { "NAME": "audioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float r = length(uv);
    float th = atan(uv.y, uv.x);
    float a = th + t + sin(r * 4.0 - t) * 1.5;
    vec2 p = vec2(cos(a), sin(a)) * r * scale;
    float f = 0.0;
    for (int i = 1; i <= 4; i++) {
        float fi = float(i);
        p += sin(p.yx * fi + t * 0.5) / fi;
        f += sin(p.x - p.y);
    }
    float audioBoost = 1.0 + pow(clamp(audioLow, 0.0, 1.0), 2.5) * 1.5;
    vec3 col = vec3(0.0);
    col.r = 0.5 + 0.5 * sin(f + hueShift);
    col.g = 0.5 + 0.5 * sin(f + hueShift + 2.094);
    col.b = 0.5 + 0.5 * sin(f + hueShift + 4.188);
    col *= glow * audioBoost * smoothstep(1.5, 0.1, r);
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
